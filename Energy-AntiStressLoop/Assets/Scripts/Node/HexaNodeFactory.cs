using UnityEngine;

public class HexaNodeFactory : NodeFactoryBase
{ public override NodeBase CreateFromPreset(GridItem preset)
    {
        return Object.Instantiate(base.prefab).GetComponent<HexNode>();
    }

    public HexaNodeFactory(GameObject prefab)
    { 
        this.prefab = prefab;
    }
}
