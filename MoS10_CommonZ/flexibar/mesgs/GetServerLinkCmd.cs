namespace FlexiBarStub4.flexibar.mesgs
{
    public class GetServerLinkCmd : SmallCmd<GetServerLinkReply>
    {
        public GetServerLinkCmd() : base(MesgTypes.GET_SERVER_LINK)
        {
        }
    }
}