using UnityEngine;
using UnityEngine.UI;

namespace RooftopRunner
{
    public sealed class MyRoof : MonoBehaviour
    {
        static readonly string[] Categories = { "Lighting", "Furniture", "Water tanks", "Kites", "Pets" };
        static readonly Color Ink = new Color(.105f,.075f,.14f,.97f), Tile = new Color(.23f,.18f,.23f),
            Selected = new Color(.42f,.27f,.18f), Gold = new Color(1,.68f,.29f), Cream = new Color(1,.95f,.84f);
        readonly Image[] placed = new Image[5], tabs = new Image[5];
        readonly Button[] cards = new Button[2];
        readonly Image[] thumbs = new Image[2];
        readonly Text[] names = new Text[2], prices = new Text[2];
        readonly Sprite[] sprites = new Sprite[8];
        GameController game;
        Transform safe;
        RectTransform overlay;
        Text balance, actionLabel;
        Button action;
        int selected;
        bool preview;
        Text previewLabel;
        public bool IsOpen => overlay && overlay.gameObject.activeSelf;
        public void Initialize(HomeScreen home)
        {
            game = home.game; safe = home.safeContent;
            var entry = MakeButton(safe,"My Roof",.705f,.90f,.839f,.97f,"MY ROOF",19,Selected);
            entry.transform.SetSiblingIndex(home.settings.transform.GetSiblingIndex());
            entry.onClick.AddListener(Open);
        }
        public void Open()
        {
            if (game.State != GameController.RunState.Start) return;
            if (!overlay) Build();
            overlay.gameObject.SetActive(true); SelectCategory(0);
        }
        public void Close() { if (overlay) overlay.gameObject.SetActive(false); }
        void Build()
        {
            overlay = Box(safe,"My Roof terrace",0,0,1,1);
            var background = overlay.gameObject.AddComponent<Image>();
            background.sprite = Resources.Load<Sprite>("MyRoof/Terrace");
            var atlas = Resources.Load<Texture2D>("MyRoof/Items");
            for(int i=0;i<sprites.Length;i++)
            {
                int w=atlas.width/4, h=atlas.height/2;
                sprites[i]=Sprite.Create(atlas,new Rect(i%4*w,(1-i/4)*h,w,h),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
            }
            placed[3]=Art(overlay,"Kite",.78f,.56f,.97f,.93f);
            placed[2]=Art(overlay,"Water tank",.78f,.21f,.97f,.69f);
            placed[1]=Art(overlay,"Furniture",.44f,.10f,.77f,.46f);
            placed[0]=Art(overlay,"Lighting",.53f,.51f,.65f,.79f);
            placed[4]=Art(overlay,"Pet",.70f,.09f,.82f,.28f);
            var panel=Box(overlay,"Decoration menu",.026f,.064f,.414f,.943f);
            panel.gameObject.AddComponent<Image>().color=Ink;
            Label(panel,"Title",.055f,.86f,.62f,.98f,"MY ROOF",34);
            balance=Label(panel,"Coin balance",.62f,.87f,.96f,.98f,"",22);
            balance.color=Gold;
            Label(panel,"Shop title",.04f,.77f,.96f,.85f,"ROOFTOP DECORATIONS",17);
            for(int i=0;i<Categories.Length;i++)
            {
                int category=i;
                var b=MakeButton(panel,Categories[i],.045f,.625f-i*.128f,.35f,.74f-i*.128f,Categories[i],18,Tile);
                tabs[i]=b.GetComponent<Image>(); b.onClick.AddListener(()=>SelectCategory(category));
            }
            for(int i=0;i<2;i++)
            {
                int slot=i;
                var card=MakeButton(panel,"Item "+i,.38f,.46f-i*.29f,.955f,.74f-i*.29f,"",16,Tile);
                cards[i]=card; thumbs[i]=Art(card.transform,"Icon",.02f,.09f,.43f,.91f);
                names[i]=Label(card.transform,"Name",.44f,.47f,.97f,.85f,"",20);
                prices[i]=Label(card.transform,"Price",.44f,.15f,.97f,.47f,"",17);
                prices[i].color=Gold;
                card.onClick.AddListener(()=>{selected=First(RoofInventory.Catalog[selected].category)+slot; preview=true; Refresh();});
            }
            action=MakeButton(panel,"Place item",.38f,.055f,.955f,.148f,"",19,Selected);
            actionLabel=action.GetComponentInChildren<Text>();
            action.onClick.AddListener(()=>{game.Roof.Apply(selected,game.TotalCoins);preview=false;Refresh();});
            previewLabel=Label(overlay,"Preview caption",.46f,.025f,.76f,.085f,"",17);
            var exit=MakeButton(overlay,"Save and exit",.785f,.025f,.979f,.108f,"SAVE & EXIT",19,Ink);
            exit.onClick.AddListener(Close);
        }
        static int First(int category) => System.Array.FindIndex(RoofInventory.Catalog,item=>item.category==category);
        void SelectCategory(int category)
        {
            preview=false;
            selected=First(category);
            for(int i=0;i<sprites.Length;i++) if(RoofInventory.Catalog[i].category==category && game.Roof.Placed(i)) selected=i;
            Refresh();
        }
        void Refresh()
        {
            var inventory=game.Roof;
            int available=inventory.Balance(game.TotalCoins);
            var item=RoofInventory.Catalog[selected];
            balance.text=available+" COINS";
            for(int i=0;i<tabs.Length;i++)
            {
                tabs[i].color=i==item.category ? Selected : Tile;
                placed[i].enabled=false;
            }
            for(int i=0;i<sprites.Length;i++)
                if(inventory.Placed(i)) {var img=placed[RoofInventory.Catalog[i].category];img.sprite=sprites[i];img.enabled=true;}
            // Preview the selected item before the explicit purchase or placement.
            bool showingPreview=preview && !inventory.Placed(selected);
            previewLabel.text=showingPreview ? "Preview  ·  "+item.name : "";
            if(showingPreview) { placed[item.category].sprite=sprites[selected]; placed[item.category].enabled=true; }
            for(int slot=0;slot<cards.Length;slot++)
            {
                int id=First(item.category)+slot;
                bool exists=id<sprites.Length && RoofInventory.Catalog[id].category==item.category;
                cards[slot].gameObject.SetActive(exists);
                if(!exists) continue;
                cards[slot].GetComponent<Image>().color=id==selected ? Selected : Tile;
                thumbs[slot].sprite=sprites[id]; names[slot].text=RoofInventory.Catalog[id].name;
                prices[slot].text=inventory.Placed(id)?"PLACED":inventory.Owns(id)?"OWNED":RoofInventory.Catalog[id].price+" coins";
            }
            bool owned=inventory.Owns(selected);
            action.interactable=owned || available>=item.price;
            actionLabel.text=inventory.Placed(selected)?"REMOVE":owned?"PLACE ON ROOF":available>=item.price?"BUY & PLACE  ·  "+item.price:"NEED "+(item.price-available)+" MORE COINS";
        }
        void OnDestroy() { foreach(var sprite in sprites) if(sprite) Destroy(sprite); }
        static RectTransform Box(Transform parent,string name,float x,float y,float right,float top)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);rect.anchorMin=new Vector2(x,y);rect.anchorMax=new Vector2(right,top);
            rect.offsetMin=rect.offsetMax=Vector2.zero;return rect;
        }
        static Image Art(Transform parent,string name,float x,float y,float right,float top)
        {
            var img=Box(parent,name,x,y,right,top).gameObject.AddComponent<Image>();
            img.preserveAspect=true;img.raycastTarget=false;return img;
        }
        static Text Label(Transform parent,string name,float x,float y,float right,float top,string value,int size)
        {
            var t=Box(parent,name,x,y,right,top).gameObject.AddComponent<Text>();
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=value;t.fontSize=size;t.fontStyle=FontStyle.Bold;
            t.alignment=TextAnchor.MiddleCenter;t.resizeTextForBestFit=true;t.resizeTextMinSize=9;t.resizeTextMaxSize=size;
            t.color=Cream;t.raycastTarget=false;return t;
        }
        static Button MakeButton(Transform parent,string name,float x,float y,float right,float top,string caption,int size,Color tint)
        {
            var rect=Box(parent,name,x,y,right,top);var img=rect.gameObject.AddComponent<Image>();img.color=tint;
            var b=rect.gameObject.AddComponent<Button>();b.targetGraphic=img;b.navigation=new Navigation{mode=Navigation.Mode.None};
            Label(rect,"Label",.02f,.02f,.98f,.98f,caption,size);return b;
        }
    }
}
