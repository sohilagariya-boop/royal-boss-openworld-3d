using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class AndroidBuildConfig : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;

        PlayerSettings.companyName = "SohilAgariya";
        PlayerSettings.productName = "Royal Boss 3D";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.sohilagariya.royalboss3d");

        // 64-bit (ARM64) support ke liye IL2CPP zaroori hai
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
    }
}
