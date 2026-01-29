using UnityEngine;
using UnityEngine;
public abstract class NodeFactoryBase: INodeFactory
{
    protected GameObject prefab;
    public abstract NodeBase CreateFromPreset(GridItem preset);
}
