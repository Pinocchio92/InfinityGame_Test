public interface ICheckConnectionStrategy
{
    bool Validate(bool[] Connections,int r, int c, ConnectionChecker Context);
}