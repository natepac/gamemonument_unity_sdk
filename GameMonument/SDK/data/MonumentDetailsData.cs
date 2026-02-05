[System.Serializable]
public class MonumentDetailsData
{
	public string purchaseType;
	public string quantityType;
	public bool allowMultiplePurchases;
	public MonumentPersonalizationData personalization;
	public MonumentLimitedTime limitedTime; // can be empty {}
}