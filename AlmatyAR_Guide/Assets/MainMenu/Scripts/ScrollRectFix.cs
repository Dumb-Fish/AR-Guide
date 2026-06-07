using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectFix : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ScrollRect horizontalScroll;
    public ScrollRect parentScroll;

    private bool isHorizontal;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))
        {
            isHorizontal = true;
            horizontalScroll.OnBeginDrag(eventData);
            parentScroll.enabled = false;
        }
        else
        {
            isHorizontal = false;
            parentScroll.OnBeginDrag(eventData);
            horizontalScroll.enabled = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isHorizontal)
        {
            PointerEventData fixedEventData = eventData;
            fixedEventData.delta = new Vector2(eventData.delta.x, 0f);

            horizontalScroll.OnDrag(fixedEventData);
        }
        else
        {
            parentScroll.OnDrag(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isHorizontal)
            horizontalScroll.OnEndDrag(eventData);
        else
            parentScroll.OnEndDrag(eventData);

        horizontalScroll.enabled = true;
        parentScroll.enabled = true;
    }
}