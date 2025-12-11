using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logic : MonoBehaviour
{
    public int player_score;
    public Text text_score;
    public GameObject game_over_screen;

    [ContextMenu("increase score")]
    public void add_score(int score_to_add)
    {
        player_score += score_to_add;
        text_score.text = player_score.ToString();
    }

    public void restart_game()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void game_over()
    {
        game_over_screen.SetActive(true);
    }
}
