using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Manager
{
    public class MainManager : MonoBehaviour
    {
        public Brick brickPrefab;
        public int lineCount = 6;
        public Rigidbody ball;

        public Text bestScoreText;
        public Text scoreText;
        public GameObject gameOverText;

        private bool _started;
        private int _points;

        private bool _gameOver;

        // MIGRATED: InputAction replaces Input.GetKeyDown(KeyCode.Space)
        private InputAction _launchAction;

        // MIGRATED: bind the Space key as a button action
        private void Awake()
        {
            _launchAction = new InputAction("Launch", InputActionType.Button, "<Keyboard>/space");
        }

        // MIGRATED: enable the action while the component is active
        private void OnEnable()
        {
            _launchAction.Enable();
        }

        // MIGRATED: disable the action when the component is inactive
        private void OnDisable()
        {
            _launchAction.Disable();
        }

        // Start is called before the first frame update
        private void Start()
        {
            const float step = 0.6f;
            var perLine = Mathf.FloorToInt(4.0f / step);
            var pointCountArray = new [] {1,1,2,2,5,5};

            AddPoint(0);
            UpdateBestScoreText();

            for (var i = 0; i < lineCount; ++i)
            {
                for (var x = 0; x < perLine; ++x)
                {
                    var position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                    var brick = Instantiate(brickPrefab, position, Quaternion.identity);
                    brick.pointValue = pointCountArray[i];
                    brick.onDestroyed.AddListener(AddPoint);
                }
            }
        }

        private void Update()
        {
            if (!_started)
            {
                if (_launchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
                {
                    _started = true;
                    var randomDirection = Random.Range(-1.0f, 1.0f);
                    var forceDir = new Vector3(randomDirection, 1, 0);
                    forceDir.Normalize();

                    ball.transform.SetParent(null);
                    ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
                }
            }
            else if (_gameOver)
            {
                if (_launchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
            }
        }

        private void AddPoint(int point)
        {
            _points += point;
            scoreText.text = $"{GameManager.Instance.PlayerName} Score : {_points}";
        }

        private void UpdateBestScoreText()
        {
            var bestScore = GameManager.Instance ? GameManager.Instance.ScoreRank.BestScore : null;

            if (bestScore == null)
            {
                bestScoreText.gameObject.SetActive(false);
                return;
            }
            bestScoreText.gameObject.SetActive(true);
            bestScoreText.text = $"Best Score : {bestScore.playerName} : {bestScore.score}";
        }

        public void GameOver()
        {
            if (GameManager.Instance)
            {
                GameManager.Instance.SaveScore(_points);
                UpdateBestScoreText();
            }

            _gameOver = true;
            gameOverText.SetActive(true);
        }
    }
}
