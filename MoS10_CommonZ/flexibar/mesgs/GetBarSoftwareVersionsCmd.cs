namespace FlexiBarStub4.flexibar.mesgs
{
    public class GetBarSoftwareVersionsCmd : SmallCmd<GetBarSoftwareVersionsReply>
    {
        public GetBarSoftwareVersionsCmd() : base(MesgTypes.GET_BAR_SOFTWARE_VERSIONS)
        {
        }
    }

}
