public static class GridItemPresets
{
    public static GridItem[] SquarePresets = new GridItem[]
{
    new GridItem { Name="Empty",   Node=new NodeData{ ItemShape=NodeType.None,     Connections=new bool[]{ false,false,false,false } }, RotationIndex=0 },
    new GridItem { Name="Source_Single",   Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,false,false,false } }, RotationIndex=0 },
    new GridItem { Name="Source_Straight",   Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,false,true,false } }, RotationIndex=0 },
    new GridItem { Name="Source_Corner",     Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,true,false,false } }, RotationIndex=0 },
    new GridItem { Name="Source_TJunction",  Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,true,true,false } },  RotationIndex=0 },
    new GridItem { Name="Source_Cross",      Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,true,true,true } },   RotationIndex=0 },

    new GridItem { Name="Connection_Straight",  Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,false,true,false } }, RotationIndex=0 },
    new GridItem { Name="Connection_Corner",    Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,true,false,false } }, RotationIndex=0 },
    new GridItem { Name="Connection_TJunction", Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,true,true,false } },  RotationIndex=0 },
    new GridItem { Name="Connection_Cross",     Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,true,true,true } },   RotationIndex=0 },

    new GridItem { Name="Consumer_Single",      Node=new NodeData{ ItemShape=NodeType.Consumer,   Connections=new bool[]{ true,false,false,false } }, RotationIndex=0 },
    new GridItem { Name="Consumer_Straight", Node=new NodeData{ ItemShape=NodeType.Consumer,   Connections=new bool[]{ true,false,true,false } },  RotationIndex=0 },
    new GridItem { Name="Consumer_Corner",      Node=new NodeData{ ItemShape=NodeType.Consumer,   Connections=new bool[]{ true,true,false,false } }, RotationIndex=0 },
    new GridItem { Name="Consumer_TJunction", Node=new NodeData{ ItemShape=NodeType.Consumer,   Connections=new bool[]{ true,true,true,false } },  RotationIndex=0 }

};

    public static GridItem[] HexPresets = new GridItem[]
 {
    new GridItem { Name="Empty",    Node=new NodeData{ ItemShape=NodeType.None,     Connections=new bool[]{ false, false,false, false, false,false } }, RotationIndex=0 },
    new GridItem { Name="Source_Straight",    Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,false,false,true,false,false } }, RotationIndex=0 },
    new GridItem { Name="Source_Corner",      Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,true,false,false,false,false } }, RotationIndex=0 },
    new GridItem { Name="Source_ThreeWay",    Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,true,true,false,false,false } },  RotationIndex=0 },
    new GridItem { Name="Source_FourWay",     Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,true,true,true,false,false } },   RotationIndex=0 },
    new GridItem { Name="Source_Ring",        Node=new NodeData{ ItemShape=NodeType.Source,     Connections=new bool[]{ true,true,true,true,true,true } },    RotationIndex=0 },

    new GridItem { Name="Connection_Straight", Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,false,false,true,false,false } }, RotationIndex=0 },
    new GridItem { Name="Connection_Corner",   Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,true,false,false,false,false } }, RotationIndex=0 },
    new GridItem { Name="Connection_ThreeWay", Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,true,true,false,false,false } },  RotationIndex=0 },
    new GridItem { Name="Connection_FourWay",  Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,true,true,true,false,false } },   RotationIndex=0 },
    new GridItem { Name="Connection_Ring",     Node=new NodeData{ ItemShape=NodeType.Connection, Connections=new bool[]{ true,true,true,true,true,true } },    RotationIndex=0 },

    new GridItem { Name="Consumer_End",        Node=new NodeData{ ItemShape=NodeType.Consumer,   Connections=new bool[]{ true,false,false,false,false,false } }, RotationIndex=0 },
    new GridItem { Name="Consumer_Straight",   Node=new NodeData{ ItemShape=NodeType.Consumer,   Connections=new bool[]{ true,false,false,true,false,false } }, RotationIndex=0 }
 };

    public static GridItem[] GetPresets(GridType gridType)
    {
        switch (gridType)
        {
            case GridType.Hexagon:
                return HexPresets;
            case GridType.Square:
            default:
                return SquarePresets;
        }
    }
}