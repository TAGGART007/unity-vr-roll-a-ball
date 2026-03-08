using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ground : MonoBehaviour ,IPointerClickHandler
{
    // Start is called before the first frame update
    public PlayerController player;

    // Will work for clicks and Cardboard trigger presses
    public void OnPointerClick(PointerEventData eventData)
    {
        player.SetMoveTowardsPoint(eventData.pointerCurrentRaycast.worldPosition);
    }
}
