class CanHoFactory : TinBDSFactory
{
    public override TinBDS TaoTinBDS()
    {
        return new CanHo();
    }
}