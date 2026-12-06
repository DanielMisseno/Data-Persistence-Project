using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Manager
{
    public class GameManager : MonoBehaviour
    {
        [Serializable]
        public class ScoreData
        {
            public string playerName;
            public int score;
        }

        [Serializable]
        public class ScoreRankData
        {
            public ScoreData[] scores = {};

            public ScoreData BestScore => scores.OrderByDescending(o => o.score).FirstOrDefault();
        }
        
        public static GameManager Instance { get; private set; }
        private static readonly string ScoreRankFileName = "/savefile.json"; 
        
        public string PlayerName { get; private set; }
        public ScoreRankData ScoreRank { get; private set; }

        public void LoadScore()
        {
            var path = Application.persistentDataPath + ScoreRankFileName;
            ScoreRank ??= new ScoreRankData();

            if (!File.Exists(path)) return;

            var json = File.ReadAllText(path);
            ScoreRank = JsonUtility.FromJson<ScoreRankData>(json);
        }

        public void SaveScore(int score)
        {
            ScoreRank ??= new ScoreRankData();

            if (ScoreRank.BestScore != null && score <= ScoreRank.BestScore.score) return;

            var bestScore = new ScoreData()
            {
                playerName = PlayerName,
                score = score,
            };

            ScoreRank.scores = ScoreRank.scores.Prepend(bestScore).Take(10).ToArray();

            var json = JsonUtility.ToJson(ScoreRank);
            File.WriteAllText(Application.persistentDataPath + ScoreRankFileName, json);
        }

        public void OnPlayerNameInputChanged(string newName)
        {
            PlayerName = newName;
        }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            PlayerName = string.Empty;
            DontDestroyOnLoad(gameObject);
            LoadScore();
        }
    }
}
