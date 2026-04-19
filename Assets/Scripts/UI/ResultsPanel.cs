/// <summary>
/// Eredmény panel – a verseny fázis végén jelenik meg.
/// Ugyanolyan mint a CompetitorListPanel, de a vissza gomb a főmenübe irányít
/// és nem mutatja a forduló feliratot.
/// </summary>
public class ResultsPanel : CompetitorListPanel
{
    protected override bool ShowPhaseLabel => false;

    public override void OnBackClicked()
    {
        PanelManager.Instance.GoToMainMenu();
    }
}
