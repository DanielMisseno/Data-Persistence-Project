using System.Collections;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UI
{
    public class UIStartMenu : MonoBehaviour
    {
        public TMP_Text validationNameMessage;

        public void OnStartButtonClick()
        {
            if (GameManager.Instance.PlayerName.Trim().Length == 0)
            {
                SetValidationMessage(validationNameMessage, "You must enter a player name.");
                return;
            }
            SceneManager.LoadScene(1);
        }

        public void OnQuitButtonClick()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void SetValidationMessage(TMP_Text validationText, string message, bool blink = true)
        {
            if (!validationText) return;
            validationText.gameObject.SetActive(true);
            validationText.text = message;
            if (blink)
            {
                StartCoroutine(BlinkText(validationText));
            }
        }

        private IEnumerator BlinkText(TMP_Text text, float blinkCount = 4)
        {
            if (!text) yield break;

            var originalColor = text.color;

            while (blinkCount > 0)
            {
                text.color = (text.color == originalColor) ? Color.white : originalColor;
                blinkCount -= 0.5f;
                yield return new WaitForSeconds(0.2f);
            }

            text.color = originalColor;
        }
    }
}
