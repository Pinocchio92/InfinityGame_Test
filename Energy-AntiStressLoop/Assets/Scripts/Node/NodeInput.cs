using UnityEngine;
using UnityEngine.EventSystems;

public class NodeInput : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    public IRotateAbleItem node;
    private void Start()
    {
        gameObject.TryGetComponent<IRotateAbleItem>(out node);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        node?.Rotate();
    }
}
