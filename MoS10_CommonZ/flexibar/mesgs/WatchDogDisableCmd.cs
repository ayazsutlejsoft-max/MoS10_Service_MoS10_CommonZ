
namespace FlexiBarStub4.flexibar.mesgs
{   /// Kokila -  10/06/2025        
    /// <summary>    
    //Command used to DisableWatchDog 
    /// </summary>
    public class WatchDogDisableCmd: SmallCmd<WatchDogDisableReply>
    {
        public WatchDogDisableCmd() : base(MesgTypes.WATCHDOG_DISABLE)
        {
        }

    }


}
