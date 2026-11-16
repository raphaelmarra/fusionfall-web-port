using System.IO;

internal class BuildOptions : BaseOptions
{
	public static AssetData.Source AssetDataSrc => AssetData.Source.XDT;

	public static string BuildProductsPath => "Assets/_BuildProducts" + Path.DirectorySeparatorChar;

	public static string BuildPlayerPath => BuildProductsPath + Path.DirectorySeparatorChar;

	public static string ExternalAssetsPath => "Assets/_ExternalAssets" + Path.DirectorySeparatorChar;

	public static string XdtTablesPath => ExternalAssetsPath + "Tables/1us_client_table" + Path.DirectorySeparatorChar;
}
