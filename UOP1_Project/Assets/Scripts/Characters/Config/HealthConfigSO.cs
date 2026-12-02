using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "HealthConfig", menuName = "EntityConfig/Health Config")]
public class HealthConfigSO : ScriptableObject
{
	[FormerlySerializedAs("_maxHealth")]
	[SerializeField] private int _initialHealth;

	public int InitialHealth => _initialHealth;

}
