using UnityEngine;
using System;
using System.Collections.Generic;

public static class ShapePatternParser
{
    public static Vector2Int[] Parse(string shapePattern)
    {
        if (string.IsNullOrEmpty(shapePattern)) return new Vector2Int[] { Vector2Int.zero };

        try
        {
            // Simple parsing for format [[-2,0],[-1,0],[0,0],[1,0],[2,0]]
            string cleaned = shapePattern.Replace("[", "").Replace("]", "");
            string[] pairs = cleaned.Split(',');
            
            List<Vector2Int> points = new List<Vector2Int>();
            for (int i = 0; i < pairs.Length; i += 2)
            {
                if (i + 1 < pairs.Length)
                {
                    int x = int.Parse(pairs[i].Trim());
                    int y = int.Parse(pairs[i+1].Trim());
                    points.Add(new Vector2Int(x, y));
                }
            }
            return points.ToArray();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error parsing shape pattern: {shapePattern}. {ex.Message}");
            return new Vector2Int[] { Vector2Int.zero };
        }
    }
}
