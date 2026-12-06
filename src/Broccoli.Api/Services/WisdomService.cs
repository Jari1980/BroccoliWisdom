using Broccoli.Api.Models;

namespace Broccoli.Api.Services;

public class WisdomService
{
    private readonly List<string> _wisdoms =
    [
        "Broccoli är inte bara en grönsak. Det är ett livet.",
        "Den som äter broccoli är bra.",
        "Broccoli är naturens sätt att säga: det här och lite snus.",
        "Livet är som broccoli – ibland lite bittert, men nyttigt i längden.",
        "En tallrik utan broccoli är en missad möjlighet.",
        "Broccoli behöver ingen marknadsföring. Den har redan klorofyll.",
        "Styrka kommer inifrån. Ibland i form av broccoli.",
        "Rom byggdes inte på en dag, men broccoli kan ätas på fem minuter.",
        "Den som underskattar broccoli har ännu inte förstått livet.",
        "Varje broccolibukett är ett litet steg mot storhet."
    ];

    private Wisdom? _currentWisdom;

    public WisdomService()
    {
        SetNextWisdom();
    }

    public Wisdom GetCurrentWisdom()
    {
        return _currentWisdom!;
    }

    public Wisdom SetNextWisdom()
    {
        int nextIndex;

        do
        {
            nextIndex = Random.Shared.Next(_wisdoms.Count);
        }
        while (_currentWisdom != null &&
               _wisdoms[nextIndex] == _currentWisdom.Text);

        _currentWisdom = new Wisdom(
            nextIndex + 1,
            _wisdoms[nextIndex],
            DateTime.UtcNow
        );

        return _currentWisdom;
    }
}