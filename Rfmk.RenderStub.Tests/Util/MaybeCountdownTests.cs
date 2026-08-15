using Rfmk.RenderStub.Util;

namespace Rfmk.RenderStub.Tests.Util;

public class MaybeCountdownTests
{
    [Fact]
    public void TakeOnce_TwoInCountdown_Completed()
    {
        var countdown = new MaybeCountdown(2);
        Assert.True(countdown.TryTake());
        Assert.False(countdown.Completed);
        
        Assert.True(countdown.TryTake());
        Assert.True(countdown.Completed);
        
        Assert.False(countdown.TryTake());
        Assert.True(countdown.Completed);
    }
    
    [Fact]
    public void TakeMany_MoreThanCount_Completed()
    {
        var countdown = new MaybeCountdown(2);
        for (var i = 0; i < 100; i++)
        {
            countdown.TryTake();
        }
        Assert.True(countdown.Completed);
    }

    [Fact]
    public void Completed_HasCounters_ReturnsFalse()
    {
        var countdown = new MaybeCountdown(2);
        countdown.TryTake();
        Assert.False(countdown.Completed);
    }

    [Fact]
    public void Completed_NeverTaken_ReturnsFalse()
    {
        var countdown = new MaybeCountdown(1);
        Assert.False(countdown.Completed);
    }

    [Fact]
    public void Completed_ZeroCounts_ReturnsTrue()
    {
        var countdown = new MaybeCountdown(0);
        Assert.True(countdown.Completed);
    }

    [Fact]
    public void CompletedAndManyTakes_InfiniteCountdown_ReturnsFalse()
    {
        var countdown = new MaybeCountdown(null);
        for (var i = 0; i < 100; i++)
        {
            countdown.TryTake();
        }
        Assert.False(countdown.Completed);
    }

    [Fact]
    public void ZeroAsInactive_InfiniteCountdown_ReturnsFalse()
    {
        var countdown = MaybeCountdown.ZeroAsInactive(0);
        for (var i = 0; i < 100; i++)
        {
            countdown.TryTake();
        }
        Assert.False(countdown.Completed);
    }

    [Fact]
    public void ZeroAsInactive_AllTaken_ReturnsTrue()
    {
        var countdown = MaybeCountdown.ZeroAsInactive(100);
        for (var i = 0; i < 100; i++)
        {
            countdown.TryTake();
        }
        Assert.True(countdown.Completed);
    }
}
