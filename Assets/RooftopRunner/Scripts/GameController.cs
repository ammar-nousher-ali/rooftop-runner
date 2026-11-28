using UnityEngine;
using UnityEngine.InputSystem;
namespace RooftopRunner
{
    public sealed class GameController : MonoBehaviour
    {
        public enum RunState { Start, Running, Paused, GameOver }
        public Runner runner;
        public RooftopGenerator rooftops;
        public FollowCamera followCamera;
        public RunnerUI ui;
        public RunFeedback feedback;
        public CityAtmosphere atmosphere;
        public float fallHeight = -7;
        public RunState State { get; private set; }
        public int Distance { get; private set; }
        public int Best { get; private set; }
        public int Coins { get; private set; }
        public int TotalCoins { get; private set; }
        public RoofInventory Roof { get; private set; }
        public int Wallet => Roof.Balance(TotalCoins);
        const string CoinsKey = "RooftopRunner.TotalCoins";
        bool coinsPendingSave;
        const string BestKey = "RooftopRunner.BestDistance";
        void Start()
        {
            Application.targetFrameRate = 60;
            Roof = RoofInventory.Load();
            TotalCoins = Mathf.Max(0, PlayerPrefs.GetInt(CoinsKey, 0));
            Best = PlayerPrefs.GetInt(BestKey, 0);
            Prepare(); State = RunState.Start; ui.Refresh();
        }
        void Prepare()
        {
            if (feedback) feedback.ResetRun();
            if (atmosphere) atmosphere.ResetSunset();
            Time.timeScale = 1;
            Coins = 0;
            Distance = 0; rooftops.ResetRoute(this);
            runner.ResetRunner(new Vector2(0, 0.8f)); runner.Freeze(); followCamera.Snap();
        }
        public void StartRun()
        {
            Prepare(); runner.ResetRunner(new Vector2(0, 0.8f)); runner.Active = true;
            State = RunState.Running; ui.Refresh();
        }
        public void ReturnHome()
        {
            SaveProgress(); Prepare(); State = RunState.Start; ui.Refresh();
        }
        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame))
            {
                if (State == RunState.Running) Pause(); else if (State == RunState.Paused) Resume();
                else if (State == RunState.Start && ui.home) ui.home.CloseSettingsIfOpen();
            }
            if (State != RunState.Running) return;
            if (keyboard != null)
            {
                if (keyboard.spaceKey.wasPressedThisFrame) BeginCharge();
                if (keyboard.spaceKey.wasReleasedThisFrame) ReleaseCharge();
            }
            Distance = Mathf.Max(Distance, Mathf.FloorToInt(runner.transform.position.x));
            if (runner.MissedRoof || runner.transform.position.y < fallHeight) EndRun();
        }
        public bool TryCollectCoin()
        {
            if (State != RunState.Running || !runner.Active || runner.MissedRoof) return false;
            if (Coins < int.MaxValue) Coins++;
            if (TotalCoins < int.MaxValue) TotalCoins++;
            PlayerPrefs.SetInt(CoinsKey, TotalCoins);
            coinsPendingSave = true;
            if (feedback) feedback.PlayCoinPickup();
            return true;
        }
        public void BeginCharge() { if (State == RunState.Running) runner.BeginCharge(); }
        public void ReleaseCharge() { if (State == RunState.Running) runner.ReleaseCharge(); }
        public void CancelCharge() { if (runner) runner.CancelCharge(); }
        public void Pause()
        {
            if (State != RunState.Running) return;
            CancelCharge(); if (feedback) feedback.StopAudio(); SaveProgress(); State = RunState.Paused; Time.timeScale = 0; ui.Refresh();
        }
        public void Resume()
        {
            if (State != RunState.Paused) return;
            CancelCharge(); State = RunState.Running; Time.timeScale = 1; ui.Refresh();
        }
        void EndRun()
        {
            SaveProgress(); runner.Freeze(); State = RunState.GameOver; ui.Refresh();
            if (feedback) feedback.Fail();
        }
        void SaveProgress()
        {
            if (Distance > Best)
            {
                Best = Distance;
                PlayerPrefs.SetInt(BestKey, Best);
            }
            else if (!coinsPendingSave) return;
            PlayerPrefs.Save();
            coinsPendingSave = false;
        }
        void OnApplicationPause(bool paused) { if (paused) Pause(); }
        void OnApplicationFocus(bool focused) { if (!focused) Pause(); }
        void OnApplicationQuit() { SaveProgress(); }
        void OnDestroy() { Time.timeScale = 1; }
    }
}
