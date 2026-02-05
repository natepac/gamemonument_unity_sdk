using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MonumentData
{
	[ReadOnly] public int id;
	[ReadOnly] public int campaignId;
	[ReadOnly] public string title;
	[ReadOnly] public string slug;
	[ReadOnly] public string description;
	[ReadOnly] public float price;
	[ReadOnly] public int maxQuantity;
	[ReadOnly] public int soldCount;
	[ReadOnly] public string image;
	[ReadOnly] public string[] images;
	[ReadOnly] public MonumentDetailsData details;
	[ReadOnly] public string createdAt; // <-- use string, not DateTime

}