using System;
using EM.BusinessLogic.CapControls.Interfaces;
using EM.BusinessLogic.CapControls.Enum;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.CapControls.Common
{
	public class ReportHelper
	{
        //private static string _FolderImage = "/images/Folder.png";
        //private static string _ReportImage = "/images/Report.png";

        ///*	Original Color List:
        //	//"#D4E2F2",
        //	"#3333CC",
        //	"#F0B13C",
        //	"#A43752",
        //	//"#F7FF99",
        //	"#220052",
        //	"#A0CD9A",
        //	"#E30039",
        //	//"#CCFFFF",
        //	"#9200FF",
        //	"#33CCB6",
        //	"#CEFF00",
        //	"#99B3CC",
        //	"#B15A3B",
        //	"#1BD100",
        //	"#D40096",
        //	"#BF9E00",
        //	"#007399",
        //	"#FFAB66",
        //	"#D7BEA1"
        //*/
        public static string[] PreferredColors =
        {
            "#FF0000",
            "#00FF00",
            "#0000FF",
            "#8085E9",
            "#F15C80",
            "#00FFFF",
            "#800000",
            "#008000",
            "#000080",
            "#808000",
            "#800080",
            "#008080",
            "#000000",
            "#C0C0C0",
            "#808080",
            "#00CCFF",
            "#A3D3E2",
            "#90ED7D",
            "#E4D354",
            "#99CCFF",
            "#FF99CC",
            "#CC99FF",
            "#FFCC99",
            "#3366FF",
            "#33CCCC",
            "#99CC00",
            "#FFCC00",
            "#FF9900",
            "#FF6600",
            "#666699",
            "#969696",
            "#003300",
            "#339966",
            "#007265",
            "#90ED7D",
            "#C94508",
            "#993366",
            "#333399",
            "#333333"
        };

        public static string NextColor(short i, out short nexti)
        {
            if (i >= PreferredColors.Length)
                i = 0;
            string curColor = PreferredColors[i++];
            nexti = i;
            return curColor;
        }

        //public static int GetNodeID(Guid nodeGUID)
        //{
        //	int nodeID = 0;

        //	DataAccess da = new DataAccess();
        //	Dictionary<string, object> paramList = new Dictionary<string, object>();
        //	paramList.Add("@gNodeGUID", nodeGUID);

        //	DataTable dt = da.ReturnRecordset("spGetReportTreeNode", paramList);

        //	if (dt.Rows.Count > 0)
        //	{
        //		nodeID = Convert.ToInt32(dt.Rows[0]["nodeID"].ToString());
        //	}

        //	return nodeID;
        //}

        //public static void LoadReportTree(int clientID, Guid userId, UserRights rights, RadTreeNodeCollection nodes, bool forWizard, bool includeCompanyStandardReports, CapTableVersion version)
        //{
        //	ReportNodeTypes nodeType;
        //	ReportNodeTypes rootNodeType;
        //	RadTreeNode companyNode = null;

        //	DataAccess da = new DataAccess();
        //	Dictionary<string, object> paramList = new Dictionary<string, object>();
        //	paramList.Add("@nClientID", clientID);
        //	paramList.Add("@gUserID", userId);
        //	paramList.Add("@bIncludeCompanyStandard", includeCompanyStandardReports);

        //	DataSet dsResults = da.ReturnDataset("spGetReportTree", paramList);
        //	DataTable dtReportTreeResults = dsResults.Tables[0];

        //	var validVersionedReportsList = CapTableVersion.GetValidVersionedReports();

        //	// Loop through and add tree nodes
        //	foreach (DataRow row in dtReportTreeResults.Rows)
        //	{
        //		string nodeDesc = row["nodeDesc"].ToString();
        //		string readOnlyYN = row["ReadOnlyYN"].ToString();

        //		if (!version.IsCurrent && (!validVersionedReportsList.Exists(r => r == nodeDesc) || readOnlyYN == "False"))
        //			continue;

        //		nodeType = (ReportNodeTypes)Convert.ToInt16(row["nodeType"]);
        //		rootNodeType = (row["rootNodeType"] != DBNull.Value) ? (ReportNodeTypes)Convert.ToInt16(row["rootNodeType"]) : (ReportNodeTypes)Convert.ToInt16(row["nodeType"]);

        //		// Create the new node
        //		RadTreeNode node = new RadTreeNode(nodeDesc, row["nodeGUID"].ToString());

        //		// Add any attributes
        //		node.Attributes["rootNodeType"] = ((int)rootNodeType).ToString();
        //		node.Attributes["ordinal"] = row["ordinal"].ToString();

        //		// This keeps a selected node from going into edit mode when you click on it
        //		node.AllowEdit = false;

        //		int reportMode = row.IsNull("reportMode") ? (int)ReportModes.Normal : Convert.ToInt32(row["reportMode"]);
        //		if (nodeType != ReportNodeTypes.Report)
        //		{
        //			node.Expanded = (nodeType != ReportNodeTypes.OtherUsersMyReport);
        //			node.Expanded = Convert.ToBoolean(row["Expanded"]);

        //			node.ImageUrl = _FolderImage;
        //			node.EnableContextMenu = true;

        //			// Setup the context menu
        //			if (forWizard)
        //			{
        //				node.ContextMenuID = "rptCtxNoMenu";
        //			}
        //			else if (rootNodeType == ReportNodeTypes.OtherUsersMyReport)
        //			{
        //				node.ContextMenuID = "rptCtxNoMenu";
        //			}
        //			else if (nodeType == ReportNodeTypes.CustomFolder)
        //			{
        //				if (rootNodeType == ReportNodeTypes.Company && !rights.HasRights("CompanyReportsRW"))
        //				{
        //					node.ContextMenuID = "rptCtxNoMenu";
        //				}
        //				else
        //				{
        //					node.ContextMenuID = "rptCtxMenu_CustomFolder";
        //				}
        //			}
        //			else if (nodeType == ReportNodeTypes.MyReport)
        //			{
        //				node.ContextMenuID = "rptCtxMenu_CreateFolder";
        //			}
        //			else if (nodeType == ReportNodeTypes.Company && rights.HasRights("CompanyReportsRW"))
        //			{
        //				node.ContextMenuID = "rptCtxMenu_CreateFolder";
        //			}
        //			else
        //			{
        //				node.ContextMenuID = "rptCtxNoMenu";
        //			}

        //			// Don't allow the root folders to be moved
        //			if (forWizard)
        //			{
        //				node.AllowDrag = false;
        //			}
        //			else if (rootNodeType == ReportNodeTypes.OtherUsersMyReport)
        //			{
        //				node.AllowDrag = false;
        //			}
        //			else if (nodeType == ReportNodeTypes.Company || nodeType == ReportNodeTypes.Default || nodeType == ReportNodeTypes.MyReport || nodeType == ReportNodeTypes.OtherUsersMyReport || nodeType == ReportNodeTypes.CompanyStandardReports)
        //			{
        //				node.AllowDrag = false;
        //			}

        //			// Don't allow anyone to move reports to the "Default Reports" folder
        //			if (forWizard)
        //			{
        //				node.AllowDrop = false;
        //			}
        //			else if (rootNodeType == ReportNodeTypes.Default || rootNodeType == ReportNodeTypes.OtherUsersMyReport || rootNodeType == ReportNodeTypes.CompanyStandardReports)
        //			{
        //				node.AllowDrop = false;
        //			}
        //			// Don't allow anyone to move reports to the "Company Reports" folder unless the user has rights
        //			else if (rootNodeType == ReportNodeTypes.Company)
        //			{
        //				node.AllowDrop = rights.HasRights("CompanyReportsRW");
        //			}
        //		}

        //		// Save report id if report
        //		if (row["reportID"] != DBNull.Value)
        //		{
        //			if (row["reportID"] != DBNull.Value)
        //				node.Attributes["reportGUID"] = row["reportGUID"].ToString();
        //			node.ImageUrl = _ReportImage;

        //			if (forWizard)
        //			{
        //				node.AllowDrop = false;
        //			}
        //			else if (rootNodeType == ReportNodeTypes.Default || rootNodeType == ReportNodeTypes.OtherUsersMyReport)
        //			{
        //				node.AllowDrop = false;
        //			}
        //			else if (rootNodeType == ReportNodeTypes.Company)
        //			{
        //				node.AllowDrop = rights.HasRights("CompanyReportsRW");
        //			}
        //			else if (rootNodeType == ReportNodeTypes.MyReport)
        //			{
        //				node.AllowDrop = true;
        //			}

        //			if (rootNodeType == ReportNodeTypes.OtherUsersMyReport || (rootNodeType == ReportNodeTypes.CompanyStandardReports && !forWizard))
        //			{
        //				node.AllowDrag = false;
        //			}

        //			// Setup the context menu
        //			bool readOnly = DataAccess.IsColumnAvailable(row, "ReadOnlyYN", true) ? Convert.ToBoolean(row["ReadOnlyYN"]) : false;

        //			node.EnableContextMenu = true;

        //			// Reports in "MyReports"
        //			if (forWizard)
        //			{
        //				node.ContextMenuID = "rptCtxAddReport";
        //				if (includeCompanyStandardReports)
        //					node.Attributes.Add("reportMode", reportMode.ToString());
        //			}
        //			else if (!readOnly && rootNodeType == ReportNodeTypes.MyReport)
        //			{
        //				node.ContextMenuID = "rptCtxMenu_ReportRW";
        //			}
        //			// Reports in "Company Reports"
        //			else if (!readOnly && rootNodeType == ReportNodeTypes.Company && rights.HasRights("CompanyReportsRW"))
        //			{
        //				node.ContextMenuID = "rptCtxMenu_ReportRW";
        //			}
        //			else
        //			{
        //				node.ContextMenuID = "rptCtxNoMenu";
        //			}
        //		}

        //		// Save node type
        //		node.Attributes["nodeType"] = row["nodeType"].ToString();

        //		if (forWizard && row["reportFolder"] != DBNull.Value)
        //		{
        //			node.Attributes["thumbnailURL"] = "/Images/ReportThumb_" + row["reportFolder"] + ".png";
        //		}

        //		// Find the parent
        //		if (row["parentNodeID"] != DBNull.Value)
        //		{
        //			RadTreeNode parent = FindNodeByValue(nodes, row["parentNodeGUID"].ToString());

        //			if (parent != null)
        //			{
        //				if (node.Text == "Insert File from Documents" && (parent.Text == "Standard Reports" || parent.Text == "Company Standard Reports") && !forWizard)
        //				{
        //					//hide Insert File from Documents report in the standard folder
        //				}
        //				else
        //				{
        //					if (node.Text == "Insert File from Documents" && !forWizard)
        //					{
        //						node.AllowDrag = false;
        //					}
        //					parent.Nodes.Add(node);
        //				}
        //			}
        //		}
        //		else
        //		{
        //			nodes.Add(node);
        //		}

        //		// Save company node
        //		if (nodeType == ReportNodeTypes.Company)
        //		{
        //			companyNode = node;
        //		}
        //	} //foreach

        //	ValidateOtherUserFolders(nodes);
        //}
        //public static RadTreeNode FindNodeByValue(RadTreeNodeCollection nodes, string value)
        //{
        //	RadTreeNode node = null;

        //	foreach (RadTreeNode currentNode in nodes)
        //	{

        //		if (currentNode.Value == value)
        //		{
        //			node = currentNode;
        //			break;
        //		}

        //		if (currentNode.Nodes.Count > 0)
        //		{
        //			node = FindNodeByValue(currentNode.Nodes, value);

        //			if (node != null)
        //			{
        //				break;
        //			}
        //		}
        //	}

        //	return node;
        //}
        //public static ICapReportParams GetReportParams(int? clientID, Report report, string reportName, bool isWidget, Guid? userID, int capTableVersionId)
        //{
        //	string ReportNameSpace = "CapControls.Reports.";

        //	// Load report
        //	Assembly a = Assembly.GetExecutingAssembly();
        //	//            ICapReport rpt = (ICapReport)a.CreateInstance(ReportNameSpace + report.ReportFolder + "Rpt");

        //	// Load report params object 
        //	ICapReportParams rptParams = (ICapReportParams)a.CreateInstance(ReportNameSpace + report.ReportFolder + "Params");
        //	if (report.ReportXml != "" && report.ReportXml != null)
        //		rptParams = (ICapReportParams)SerializerHelper.DeSerializeAnObject(report.ReportXml, rptParams.GetType());

        //	// Populate params (this will be done by param window)
        //	if (clientID != null)
        //		rptParams.ClientID = (int)clientID;
        //	rptParams.ReportID = report.ReportID;
        //	rptParams.ReportName = reportName;
        //	rptParams.IsWidget = isWidget;
        //	rptParams.UserID = userID;
        //	rptParams.CapTableVersionID = capTableVersionId;
        //	rptParams.LoadParams();

        //	return rptParams;
        //}
        //public static List<int> GetPageInclusionsList(string pageInclusion)
        //{
        //	List<int> lstPageInclusions = new List<int>();
        //	if (!String.IsNullOrEmpty(pageInclusion))
        //	{
        //		string[] splitText = pageInclusion.Split(',');
        //		foreach (string s in splitText)
        //		{
        //			if (s.Contains("-"))
        //			{
        //				string firstNumberStr = s.Substring(0, s.IndexOf("-"));
        //				if (CapWebHelper.IsInt(firstNumberStr, false))
        //				{
        //					int firstNumber = Convert.ToInt32(firstNumberStr);
        //					string secondNumberStr = s.Substring(s.IndexOf("-") + 1);
        //					if (CapWebHelper.IsInt(secondNumberStr, false))
        //					{
        //						int secondNumber = Convert.ToInt32(secondNumberStr);
        //						for (int i = firstNumber; i <= secondNumber; i++)
        //						{
        //							lstPageInclusions.Add(Convert.ToInt32(i));
        //						}
        //					}
        //				}
        //			}
        //			else
        //			{
        //				if (CapWebHelper.IsInt(s, false))
        //				{
        //					if (Convert.ToInt32(s) <= 10000)
        //					{
        //						lstPageInclusions.Add(Convert.ToInt32(s));
        //					}
        //				}
        //			}
        //		}
        //	}
        //	return lstPageInclusions;
        //}

        ///// <summary>
        ///// For all nodes defined as OtherUsersMyReport, if there are no children nodes for that object, remove it from
        ///// the node collection.
        ///// </summary>
        ///// <param name="nodes"></param>
        //private static void ValidateOtherUserFolders(RadTreeNodeCollection nodes)
        //{
        //	List<RadTreeNode> removeNodes = new List<RadTreeNode>();
        //	string otherUsersMyReport = ((int)ReportNodeTypes.OtherUsersMyReport).ToString();

        //	foreach (RadTreeNode node in nodes)
        //	{
        //		if (node.Attributes["nodeType"] == otherUsersMyReport && node.Nodes.Count == 0)
        //			removeNodes.Add(node);
        //	} //foreach

        //	removeNodes.ForEach(n => nodes.Remove(n));
        //} //ValidateOtherUsersFolders

        [Trace]
		public static void ValidateVCCompany(ICapReportParams reportParams, int parentClientId, Guid userId)
		{
			if (reportParams.ReportMode.GetValueOrDefault(ReportModes.Normal) == ReportModes.CompanyAtVC && reportParams.SelectedClientId.HasValue)
			{
				if (!ClientInformation.CanUserAccessCompany(parentClientId, userId, reportParams.SelectedClientId.Value))
				{
					reportParams.SelectedClientGuid = null;
					reportParams.SelectedClientId = null;
				}
			}
		} //ValidateVCCompany
	} //class
} //namespace
