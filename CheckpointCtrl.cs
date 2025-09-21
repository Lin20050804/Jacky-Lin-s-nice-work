using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointCtrl : MonoBehaviour
{
    [SerializeField] SpriteRenderer CPSpr;
    [SerializeField] Light CPLight;

    [SerializeField] CheckpointCtrl NextCheckpoint;

    [SerializeField] Sprite CheckedSprite;

    [SerializeField] bool ActivateOnStart = false;

    [SerializeField] bool isFinal=false;

    [SerializeField] GameCtrl gameCtrl;

    bool PlayerChecked = false;

    bool ActivatedForPlayer=false;

    private void Start()
    {
        if(!ActivateOnStart)
        {
            CPLight.enabled = false;
            CPSpr.enabled = false;
        }
        else
        {
            ActivatedForPlayer = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(isFinal)
            {
                gameCtrl.ReachFinal(true);
                return;
            }
            if(ActivatedForPlayer && !PlayerChecked)
            {
                CheckForPlayer();
            }
        }
        else if(other.gameObject.CompareTag("AI"))
        {
            if (isFinal)
            {
                gameCtrl.ReachFinal(false);
                return;
            }
            other.gameObject.GetComponent<AICarCtrl>().UpdateTarget(NextCheckpoint.transform);
        }
    }

    void CheckForPlayer()
    {
        CPSpr.sprite = CheckedSprite;
        PlayerChecked = true;
        if (NextCheckpoint != null)
        {
            NextCheckpoint.ActivateForPlayer();
        }
        else
        {

        }
    }

    public void ActivateForPlayer()
    {
        ActivatedForPlayer = true;
        CPLight.enabled = true;
        CPSpr.enabled = true;
    }

}
