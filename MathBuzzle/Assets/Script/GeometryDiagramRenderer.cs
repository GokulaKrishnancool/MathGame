using UnityEngine;
using UnityEngine.UIElements;

namespace Script   // ← Remove if not needed
{
    [RequireComponent(typeof(UIDocument))]
    public class HomeRecordsFX : MonoBehaviour
    {
        private UIDocument _doc;

        private Label _lblHighScore;
        private Label _lblHighLevel;
        private Label _lblNewRecord;

        private VisualElement _fxLayer;
        private VisualElement _scoreCard;

        // =========================
        void OnEnable()
        {
            _doc = GetComponent<UIDocument>();
            var root = _doc.rootVisualElement;

            _lblHighScore = root.Q<Label>("LblHighScore");
            _lblHighLevel = root.Q<Label>("LblHighLevel");
            _lblNewRecord = root.Q<Label>("LblNewRecord");

            _fxLayer   = root.Q<VisualElement>("HighScoreFxLayer");
            _scoreCard = root.Q<VisualElement>("ScoreCard");

            LoadRecords();
        }

        // =========================
        void LoadRecords()
        {
            int highScore = PlayerPrefs.GetInt("HIGH_SCORE", 0);
            int highLevel = PlayerPrefs.GetInt("HIGH_LEVEL", 1);

            if (_lblHighScore != null)
                _lblHighScore.text = highScore.ToString();

            if (_lblHighLevel != null)
                _lblHighLevel.text = highLevel.ToString();
        }

        // =========================
        public bool TrySetNewRecord(int score, int level)
        {
            bool newHighScore = false;

            int oldScore = PlayerPrefs.GetInt("HIGH_SCORE", 0);
            int oldLevel = PlayerPrefs.GetInt("HIGH_LEVEL", 1);

            if (score > oldScore)
            {
                PlayerPrefs.SetInt("HIGH_SCORE", score);
                newHighScore = true;
            }

            if (level > oldLevel)
            {
                PlayerPrefs.SetInt("HIGH_LEVEL", level);
            }

            PlayerPrefs.Save();

            LoadRecords();

            if (newHighScore)
                PlayFX();

            return newHighScore;
        }

        // =========================
        void PlayFX()
        {
            PulseCard();
            ShowBanner();
            SpawnParticles();
        }

        // =========================
        void PulseCard()
        {
            if (_scoreCard == null) return;

            _scoreCard.AddToClassList("pulse");

            _scoreCard.schedule.Execute(() =>
            {
                _scoreCard.RemoveFromClassList("pulse");
            }).ExecuteLater(250);
        }

        // =========================
        void ShowBanner()
        {
            if (_lblNewRecord == null) return;

            _lblNewRecord.RemoveFromClassList("hidden");
            _lblNewRecord.AddToClassList("show");

            _lblNewRecord.schedule.Execute(() =>
            {
                _lblNewRecord.RemoveFromClassList("show");
            }).ExecuteLater(1800);
        }

        // =========================
        void SpawnParticles()
        {
            if (_fxLayer == null) return;

            for (int i = 0; i < 14; i++)
            {
                var star = new Label("★");

                star.style.position = Position.Absolute;
                star.style.left = Length.Percent(50);
                star.style.top  = Length.Percent(50);
                star.style.fontSize = 16 + Random.Range(0, 14);
                star.style.color = Random.ColorHSV();

                _fxLayer.Add(star);

                Vector2 dir = Random.insideUnitCircle.normalized * 140f;

                float time = 0f;

                star.schedule.Execute(() =>
                {
                    time += 0.04f;

                    float x = dir.x * time * 2f;
                    float y = dir.y * time * 2f;

                    star.style.translate = new Translate(x, y, 0);
                    star.style.opacity = 1f - time;

                    if (time >= 1f)
                        star.RemoveFromHierarchy();

                }).Every(16);
            }
        }
    }
}
