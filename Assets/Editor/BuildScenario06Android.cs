using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildScenario06Android
{
    [MenuItem("Banco Andino/Escenario 06/Compilar APK Android")]
    public static void BuildAndroidApk()
    {
        var outputPath = Environment.GetEnvironmentVariable("BANCO_ANDINO_APK_OUTPUT");
        if (string.IsNullOrWhiteSpace(outputPath))
            outputPath = Path.Combine("Builds", "BancoAndino_06_RespuestaIncidentes.apk");
        outputPath = Path.GetFullPath(outputPath);

        var scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();
        if (scenes.Length == 0)
            throw new InvalidOperationException("No hay escenas activas en Build Settings.");

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        });

        var summary = report.summary;
        Debug.Log("Banco Andino APK: " + summary.result + " · " + summary.totalSize + " bytes · " + outputPath);
        if (summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("La compilación Android terminó con " + summary.result + " y " + summary.totalErrors + " errores.");
    }
}
