using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class collectHeart : MonoBehaviour
{


    public AudioClip heartSound ;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other){
        if (other.tag=="Player"){
            PlayerStatus.lives++;
            PlayerStatus.hasHeart=true;
            AudioManager.Instance.PlayMusicSFX(heartSound);
            SceneManager.LoadScene(1);
            Destroy(gameObject);
        }
    }
}
