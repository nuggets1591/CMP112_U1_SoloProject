using TMPro;
using UnityEngine;

public class ScoreUi : MonoBehaviour
{
    public Transform target;
    public TextMeshProUGUI ScoreText;
    float currentScore = 0;


    // Update is called once per frame
    void Update()
    {
        //holds the generic y value
        float score = Mathf.Round(target.position.y);
        // if the current y value is geater than high score, set it to the current y
        if (score > currentScore)
        {
            currentScore = score;
        }
        ScoreText.text = "Score: " + currentScore;
    }
}
