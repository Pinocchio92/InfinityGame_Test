using UnityEngine;

public class SquareNodeFactory : NodeFactoryBase
{
    public override NodeBase CreateFromPreset(GridItem preset)
    {
        return Object.Instantiate(prefab).GetComponent<SquareNode>();
    }

    public SquareNodeFactory(GameObject prefab)
    {
        this.prefab = prefab;
    }
}
