using UnityEngine;
using UnityEngine.UI;

namespace NailBalance
{
    public class GameUI : MonoBehaviour
    {
        public enum ScreenKind { Menu, LevelSelect, Game, Tutorial, Failure, Success, LevelComplete, Complete }

        [Header("Saved screen objects")]
        public GameObject menu, levelSelect, hud, tutorial, failure, success, levelComplete, complete;
        public Button[] taskButtons;

        [Header("Level Select Colors")]
        public Color completedColor = new Color(0.45f, 0.80f, 0.45f);
        public Color availableColor = new Color(0.98f, 0.82f, 0.30f);
        public Color lockedColor = new Color(0.65f, 0.65f, 0.65f);

        [Header("Game HUD")]
        public Text levelLabel, taskLabel, nailsLabel, statusLabel, angleLabel;
        public Slider angleSlider;
        public Button dropButton;
        public Image stabilityFill;
        public Image stabilityTrack;

        [Header("Results")]
        public Text failureReason, successScore, levelScore, finalScore;
        public GameController game;

        public void Show(ScreenKind screen)
        {
            menu.SetActive(screen == ScreenKind.Menu || screen == ScreenKind.Tutorial);
            if (levelSelect) levelSelect.SetActive(screen == ScreenKind.LevelSelect);
            hud.SetActive(
                screen != ScreenKind.Menu &&
                screen != ScreenKind.LevelSelect &&
                screen != ScreenKind.Tutorial);
            if (tutorial) tutorial.SetActive(screen == ScreenKind.Tutorial);
            failure.SetActive(screen == ScreenKind.Failure);
            success.SetActive(screen == ScreenKind.Success);
            levelComplete.SetActive(screen == ScreenKind.LevelComplete);
            complete.SetActive(screen == ScreenKind.Complete);

            if (screen == ScreenKind.LevelSelect)
                RefreshLevelSelect();
        }

        public void RefreshLevelSelect()
        {
            if (taskButtons == null) return;
            for (int i = 0; i < taskButtons.Length; i++)
            {
                bool completed = game.CompletedTasks[i];
                bool unlocked = i <= game.NextTask;

                taskButtons[i].interactable = unlocked;

                if (completed)
                    taskButtons[i].image.color = completedColor;
                else if (unlocked)
                    taskButtons[i].image.color = availableColor;
                else
                    taskButtons[i].image.color = lockedColor;
            }
        }

        public void Refresh()
        {
            PuzzleDefinition puzzle = game.CurrentPuzzle;
            if (!puzzle) return;

            levelLabel.text = $"{game.LevelIndex + 1}";
            taskLabel.text = $"Задача {game.TaskIndex + 1} / 4";
            nailsLabel.text = (puzzle.nails.Length - game.DroppedCount).ToString();
            bool isStabilizing = game.DroppedCount == puzzle.nails.Length && game.StableTime > 0f;
            if (stabilityTrack)
                stabilityTrack.gameObject.SetActive(isStabilizing);
            if (stabilityFill)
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
            angleLabel.text = $"Угол   {Mathf.RoundToInt(angle)}°";
        }

        public void ChangeAngle(float angle) => game.SetAngle(angle);
    }
}