using System;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIScoreRank : MonoBehaviour
    {
        public GameObject rankListRowPrefab;
        public VerticalLayoutGroup rankListLayout;

        private void OnEnable()
        {
            if (rankListLayout && rankListRowPrefab)
            {
                // Removes all items but the header.
                for (var i = 1; i < rankListLayout.transform.childCount; i++)
                {
                    var rankListRow = rankListLayout.transform.GetChild(i).gameObject;
                    Destroy(rankListRow);
                }

                var scores = GameManager.Instance ? GameManager.Instance.ScoreRank.scores : null;

                if (scores == null) return;

                foreach (var scoreRankScore in scores)
                {
                    var rankListRow = Instantiate(rankListRowPrefab, rankListLayout.transform);
                    var rankText = rankListRow.transform.Find("Cell_0")?.GetComponentInChildren<TMP_Text>();
                    var playerNameText = rankListRow.transform.Find("Cell_1")?.GetComponentInChildren<TMP_Text>();
                    var scoreText = rankListRow.transform.Find("Cell_2")?.GetComponentInChildren<TMP_Text>();
                    var rankNumber = Array.IndexOf(scores, scoreRankScore) + 1;

                    if (rankText) rankText.text = "Rank " + rankNumber.ToString("00");
                    if (playerNameText) playerNameText.text = scoreRankScore.playerName;
                    if (scoreText) scoreText.text = scoreRankScore.score.ToString();
                }
            }
        }
    }
}
