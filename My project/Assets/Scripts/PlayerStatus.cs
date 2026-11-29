using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class PlayerStatus : MonoBehaviour
{
    public Image healthBar;
    public TextMeshProUGUI scoreUI;

    public static int health=2;
    public static int lives=0;
    public static int score=0;
    public static bool hasHeart=false;

    private float FlickerTime =0f;
    public float FlickerDuration=0.1f;

    private SpriteRenderer sr;

    public bool isImmune=false ;
    private float immunityTime=0f;
    public float immunityDuration =1.5f;

    // Start is called before the first frame update
    void Start()
    {
        sr= GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isImmune==true){
            SpriteFlicker();
            immunityTime=immunityTime+Time.deltaTime;
            if(immunityTime>=immunityDuration){
                isImmune=false;
                sr.enabled=true;
            }
        }
        scoreUI.text= " "+score;
    }

    void SpriteFlicker(){
        if (FlickerTime<FlickerDuration){
            FlickerTime=FlickerTime+Time.deltaTime;
        }else if (FlickerTime>=FlickerDuration){
            sr.enabled =!(sr.enabled);
            FlickerTime=0;
        }

    }

    public void TakeDamage(int damage){
        if (isImmune ==false){
            health = health-damage;
            healthBar.fillAmount=health/3f;
            if (health<0){
                health=0;
            }
            if (lives>0&&health==0){
                FindObjectOfType<LevelManager>().RespawnPlayer();
                health=3;

                lives--;
                healthBar.fillAmount=health/3f;

            }
            else if (lives==0 && health==0){
                SceneManager.LoadScene(3);
                Destroy(this.gameObject);
            }
            Debug.Log("health :"+ health.ToString());
            Debug.Log("lives :"+lives.ToString());
        }
        isImmune=true;
        immunityTime=0f;

    }    
}
