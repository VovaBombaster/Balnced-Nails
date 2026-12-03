using UnityEngine;
using UnityEngine.UI;

namespace NailBalance
{
    public class GameUI : MonoBehaviour
    {
        public enum ScreenKind { Menu, Game, Failure, Success, LevelComplete, Complete }

        [Header("Saved screen objects")]
        public GameObject menu, hud, failure, success, levelComplete, complete;
        public Button nextButton;

        [Header("Game HUD")]
        public Text levelLabel, taskLabel, nailsLabel, statusLabel, angleLabel;
        public Slider angleSlider;
        public Button dropButton;
        public Image stabilityFill;

        [Header("Results")]
        public Text failureReason, successScore, levelScore, finalScore;
        public GameController game;

        public void Show(ScreenKind screen)
        {
            menu.SetActive(screen == ScreenKind.Menu);
            hud.SetActive(screen != ScreenKind.Menu);
            failure.SetActive(screen == ScreenKind.Failure);
            success.SetActive(screen == ScreenKind.Success);
            levelComplete.SetActive(screen == ScreenKind.LevelComplete);
            complete.SetActive(screen == ScreenKind.Complete);
        }

        public void Refresh()
        {
            PuzzleDefinition puzzle = game.CurrentPuzzle;
            if (!puzzle) return;

            levelLabel.text = $"{game.LevelIndex + 1}";
            taskLabel.text = $"Задача {game.TaskIndex + 1} / 4";
            nailsLabel.text = (puzzle.nails.Length - game.DroppedCount).ToString();
            stabilityFill.fillAmount = game.StableTime / 3f;
            statusLabel.text = game.DroppedCount == puzzle.nails.Length
                ? (game.StableTime > 0
                    ? $"Держится!  {game.StableTime:0.0} / 3 с"
                    : "Ждём равновесия…")
                : "";

            bool canControl = game.CanControl;
            angleSlider.interactable = dropButton.interactable = canControl;

            float angle = game.HeldNail ? Mathf.DeltaAngle(0, game.HeldNail.transform.eulerAngles.z) : 0;
            angleSlider.SetValueWithoutNotify(angle);
            angleLabel.text = $"УГОЛ   {Mathf.RoundToInt(angle)}°";
        }

        public void ChangeAngle(float angle) => game.SetAngle(angle);
    }
}