using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameMatchCard
{
    public class Card : MonoBehaviour 
    {
        public EventTrigger eventTrigger;

        public Sprite showCard;
        public Sprite hideCard;

        public Image cardtexture;
       // public bool isTap;

        public void Start()
        {
            eventTrigger=GetComponent<EventTrigger>();
            cardtexture=GetComponent<Image>();

            EventTrigger.Entry down = new EventTrigger.Entry();
            down.eventID = EventTriggerType.PointerDown;
            down.callback.AddListener((data) => OnFingerDown());
            eventTrigger.triggers.Add(down);

            EventTrigger.Entry up = new EventTrigger.Entry();
            up.eventID = EventTriggerType.PointerUp;
            up.callback.AddListener((data) => OnFingerUp());
            eventTrigger.triggers.Add(up);
        }

        public void OnFingerDown()
        {
            if (!GameControl.Instance.selectedcard.Contains(this) && GameControl.Instance.selectedcard.Count<2)
            {
                GameControl.Instance.selectedcard.Add(this);

                GameControl.Instance.CheckMatchCard();
                transform.DORotate(new Vector3(0, 180, 0), 0.1F).OnComplete(() =>
                {
                    cardtexture.sprite = showCard;
                    transform.DORotate(new Vector3(0, 0, 0), 0.1F).SetDelay(1.0f).OnComplete(() =>
                    {
                        cardtexture.sprite = hideCard;
                    });
                });

            }
            else
            {

            }

          
        }

        public void OnFingerUp()
        {

        }
    }
}

