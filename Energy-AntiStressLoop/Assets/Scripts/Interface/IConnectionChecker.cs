public interface IConnectionChecker
{
    bool ValidateNodeConnections(NodeData node , int _row, int _col);

    void RebuildConnections(int sourceRow, int sourceCol);

    void ValidateAllCircuits();
}
