using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class PurchaseData
{
	public int id;
	public string purchaseDate;
	public string transactionId;
	public string ownerName;
	public string personalMessage;
	public string approvedAt;
	public string approvalStatus;
	public bool isPersonalized;
	public string developerMessage;
	public int monumentId;
	public int userId;
	public MonumentData monument;
	public CampaignData campaign;
	public GameData game;
	public CompanyData company;
}
