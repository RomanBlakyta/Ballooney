using UnityEngine;
using System.Collections.Generic;

public class LocationRandomizer : MonoBehaviour
{
    [SerializeField] private List<BaseLocation> locationList;
    [SerializeField] private BaseLocation startLocation;
    private int middleNumberOfLIst;

    private void Start()
    {
        middleNumberOfLIst = locationList.Count / 2;
        RandomizeList(locationList);
        locationList.Insert(middleNumberOfLIst, startLocation);
        TransformLocations(locationList);
    }

    private void RandomizeList(List<BaseLocation> locationList)
    {
        for(int i = 0; i < locationList.Count - 1; i++)
        {
            var temporalNumber = UnityEngine.Random.Range(i, locationList.Count);
            BaseLocation temporalValue = locationList[temporalNumber];
            locationList[temporalNumber] = locationList[i];
            locationList[i] = temporalValue;
        }
    }

    private void TransformLocations(List<BaseLocation> locationList)
    {
        int locationSize = 2;
        
        int rows = (int)Mathf.Sqrt(locationList.Count);
        int coefOfRows = rows / 2;
        coefOfRows *= 2;
        for (int i = 0; i <= locationList.Count - 1; i++)
        {
            Vector3 locationVector = new Vector3(i % rows * locationSize - coefOfRows, i / rows * locationSize - coefOfRows, 0f);
            locationList[i].transform.position = locationVector;
        }
    }
}
