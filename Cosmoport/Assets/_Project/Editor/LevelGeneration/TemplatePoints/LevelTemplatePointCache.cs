using System.Collections.Generic;

public class LevelTemplatePointCache
{
    private readonly Dictionary<LevelTemplate, LevelTemplatePoints> _pointsByTemplate = new Dictionary<LevelTemplate, LevelTemplatePoints>();

    public LevelTemplatePoints GetPoints(LevelTemplate template)
    {
        if (_pointsByTemplate.TryGetValue(template, out LevelTemplatePoints points) == false)
        {
            points = new LevelTemplatePoints(template);
            _pointsByTemplate.Add(template, points);
        }

        return points;
    }

    public void Clear()
    {
        _pointsByTemplate.Clear();
    }
}