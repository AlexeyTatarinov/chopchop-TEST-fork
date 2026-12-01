using UnityEngine;

public class FallCatcher : MonoBehaviour
{
	[SerializeField] private PathSO _leadsToPath = default;
	[SerializeField] private PathStorageSO _pathStorage = default;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && other.TryGetComponent(out Damageable damageable))
		{
			_pathStorage.lastPathTaken = _leadsToPath;

			damageable.Kill();
		}
	}
}
