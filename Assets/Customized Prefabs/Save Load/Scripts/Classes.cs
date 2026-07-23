using MixedReality.Toolkit.UX;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[Serializable]
public class MRButtonClass
{
    public PressableButton button;
    public TMP_Text buttonText;
}

public class ListChunker
{
    public static List<List<T>> SplitList<T>(List<T> list, int chunkSize)
    {
        List<List<T>> chunks = new List<List<T>>();
        int totalChunks = (list.Count + chunkSize - 1) / chunkSize; // calculate number of chunks

        for (int i = 0; i < totalChunks; i++)
        {
            List<T> chunk = list.GetRange(i * chunkSize, Mathf.Min(chunkSize, list.Count - i * chunkSize));
            chunks.Add(chunk);
        }

        return chunks;
    }
}