using Prototype.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Prototype.Game
{
    public sealed class GameFlow : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;

        private void OnEnable() => input.RestartPressed += Restart;
        private void OnDisable() => input.RestartPressed -= Restart;

        private static void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
