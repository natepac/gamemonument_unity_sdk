using System;

[Serializable]
public class PurchasedMonumentData
{
	public int id;
	public DateTime purchaseDate;
	public string transactionId;
	public string ownerName;
	public string personalMessage;
	public DateTime approvedAt;
	public int monumentId;
	public int userId;
	public string monumentTitle;
	public float monumentPrice;
	public string campaignTitle;
	public string gameTitle;
	public string companyName;
}