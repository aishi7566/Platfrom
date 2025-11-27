using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    public AudioSource finishSound;
    public bool LevelCompleted = false;

    // Start is called before the first frame update
    void Start()
    {
        finishSound=GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player"&&!LevelCompleted)
        {
            finishSound.Play();
            LevelCompleted=true;
            Invoke("CompleteLevel",2f);
        }  
    }

    void CompleteLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
    }

    
}
