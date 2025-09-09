using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    public List<Symbol> symbols = new List<Symbol>();

    public Symbol GetRandomSymbol(){
        int totalWeight = 0;
        foreach(var s in symbols){
            totalWeight += s.weight;
        }

        int rand = Random.Range(1, totalWeight + 1);
        int cumulative = 0;

        foreach (var s in symbols){
            cumulative += s.weight;
            if (rand <= cumulative){
                return s;
            }
        }

        return symbols[0];
    }

    public List<Symbol> GetRandomSymbols(int count){
        List<Symbol> result = new List<Symbol>();

        for(int i = 0; i < count; i++){
            result.Add(GetRandomSymbol());
        }

        return result;
    }
}

