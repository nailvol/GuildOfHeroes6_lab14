public class QuestBoard {
    private readonly Guild _guild;
    private readonly List<Quest> _quests = new List<Quest>();

    public QuestBoard(Guild guild) {
        _guild = guild;
    }

    public bool AddQuest(Quest quest) {
        if (FindQuest(quest.Id) != null) {
            return false;
        }
        _quests.Add(quest);
        return true;
    }

    public Quest? FindQuest(int questId) {
        foreach (Quest quest in _quests) {
            if (quest.Id == questId) {
                return quest;
            }
        }
        return null;
    }
}
