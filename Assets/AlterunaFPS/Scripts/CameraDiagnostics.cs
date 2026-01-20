using UnityEngine;
using Cinemachine;

namespace AlterunaFPS
{
	/// <summary>
	/// Diagnostic tool to identify camera rendering issues
	/// Attach this to any GameObject in your scene to debug camera problems
	/// </summary>
	public class CameraDiagnostics : MonoBehaviour
	{
		[Header("Auto-run diagnostics on start")]
		public bool runOnStart = true;
		
		[Header("Fix Options")]
		public bool autoFixCameraIssues = false;
		
		private void Start()
		{
			if (runOnStart)
			{
				RunDiagnostics();
			}
		}
		
		[ContextMenu("Run Camera Diagnostics")]
		public void RunDiagnostics()
		{
			Debug.Log("=== CAMERA DIAGNOSTICS ===");
			
			// Find all cameras in the scene
			Camera[] allCameras = FindObjectsOfType<Camera>();
			Debug.Log($"Total cameras found: {allCameras.Length}");
			
			Camera mainCam = null;
			int enabledCount = 0;
			
			foreach (Camera cam in allCameras)
			{
				bool isEnabled = cam.enabled && cam.gameObject.activeInHierarchy;
				if (isEnabled) enabledCount++;
				
				Debug.Log($"Camera: '{cam.gameObject.name}' | " +
				          $"Enabled: {isEnabled} | " +
				          $"Tag: {cam.tag} | " +
				          $"Depth: {cam.depth} | " +
				          $"CullingMask: {cam.cullingMask} | " +
				          $"TargetDisplay: {cam.targetDisplay}");
				
				if (cam.CompareTag("MainCamera"))
				{
					mainCam = cam;
					var brain = cam.GetComponent<CinemachineBrain>();
					if (brain == null)
					{
						Debug.LogWarning($"⚠️ MainCamera '{cam.name}' is MISSING CinemachineBrain component!");
					}
					else
					{
						Debug.Log($"✓ CinemachineBrain found on MainCamera. Active VCam: {brain.ActiveVirtualCamera?.Name ?? "None"}");
					}
				}
			}
			
			if (enabledCount > 1)
			{
				Debug.LogWarning($"⚠️ WARNING: {enabledCount} cameras are enabled! This may cause rendering conflicts.");
			}
			
			// Check virtual cameras
			Debug.Log("\n=== CINEMACHINE VIRTUAL CAMERAS ===");
			CinemachineVirtualCamera[] vcams = FindObjectsOfType<CinemachineVirtualCamera>();
			Debug.Log($"Total Virtual Cameras found: {vcams.Length}");
			
			foreach (var vcam in vcams)
			{
				bool isActive = vcam.enabled && vcam.gameObject.activeInHierarchy;
				Debug.Log($"VCam: '{vcam.gameObject.name}' | " +
				          $"Enabled: {isActive} | " +
				          $"Priority: {vcam.Priority} | " +
				          $"Follow: {(vcam.Follow != null ? vcam.Follow.name : "None")}");
			}
			
			// Check for CinemachineVirtualCameraInstance
			var cameraInstance = FindObjectOfType<CinemachineVirtualCameraInstance>();
			if (cameraInstance == null)
			{
				Debug.LogError("❌ CinemachineVirtualCameraInstance not found in scene!");
			}
			else
			{
				Debug.Log($"✓ CinemachineVirtualCameraInstance found on '{cameraInstance.gameObject.name}'");
			}
			
			if (autoFixCameraIssues && mainCam != null)
			{
				ApplyFixes(allCameras, mainCam);
			}
			
			Debug.Log("=== END DIAGNOSTICS ===\n");
		}
		
		private void ApplyFixes(Camera[] allCameras, Camera mainCamera)
		{
			Debug.Log("\n=== APPLYING AUTOMATIC FIXES ===");
			
			// Disable all cameras except MainCamera
			foreach (Camera cam in allCameras)
			{
				if (cam != mainCamera && cam.enabled)
				{
					Debug.Log($"Disabling extra camera: {cam.gameObject.name}");
					cam.enabled = false;
				}
			}
			
			// Ensure MainCamera has CinemachineBrain
			if (mainCamera != null && mainCamera.GetComponent<CinemachineBrain>() == null)
			{
				Debug.Log("Adding CinemachineBrain to MainCamera");
				mainCamera.gameObject.AddComponent<CinemachineBrain>();
			}
			
			Debug.Log("=== FIXES APPLIED ===\n");
		}
		
		// Call this from Unity Inspector or code
		[ContextMenu("Disable All Cameras Except MainCamera")]
		public void DisableExtraCameras()
		{
			Camera mainCam = Camera.main;
			if (mainCam == null)
			{
				Debug.LogError("No MainCamera found!");
				return;
			}
			
			Camera[] allCameras = FindObjectsOfType<Camera>();
			foreach (Camera cam in allCameras)
			{
				if (cam != mainCam && cam.enabled)
				{
					Debug.Log($"Disabling camera: {cam.gameObject.name}");
					cam.enabled = false;
				}
			}
		}
	}
}
