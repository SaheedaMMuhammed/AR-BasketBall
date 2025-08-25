using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreManager : MonoBehaviour
{
    public int score=0;
    public int throws;
    public TMP_Text scoreText;


    private void OnEnable()
    {
        BallController.onBallThrown += BallThrown;
    }
    private void OnDisable()
    {
        BallController.onBallThrown -= BallThrown;
    }

    private void BallThrown()
    {
        throws++;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hoop"))
        {
            
            score++;
            scoreText.text = "Score: " + score;
            Audio.PlayAudio(global::AudioForGame.ScorerSound);
        }
    }
}

