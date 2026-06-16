using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SelectController : MonoBehaviour
{
    public GameObject cube;
    public Transform point;
    public List<GameObject> units;
    public LayerMask layer, layerMask;

    private Camera _cam;
    private GameObject _cubeSelection;
    private RaycastHit hit;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1) && units.Count > 0)
        {
            Ray raycast = _cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(raycast, out RaycastHit agentTarget, 100f, layer))
            {
                foreach (var el in units)
                {
                    el.GetComponent<NavMeshAgent>().SetDestination(agentTarget.point);
                }
                point.position = agentTarget.point;
            }
        } 

        if (Input.GetMouseButtonDown(0))
        {
            foreach (var el in units)
                el.transform.GetChild(0).gameObject.SetActive(false);
            units.Clear();

            Ray raycast = _cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(raycast, out hit, 100f, layer))
                _cubeSelection = Instantiate(cube,
                    new Vector3(hit.point.x, 1, hit.point.z),
                    Quaternion.identity);
        }

        if (_cubeSelection)
        {
            Ray raycast = _cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(raycast, out RaycastHit hitDrag, 100f, layer))
            {
                float xScale = (hit.point.x - hitDrag.point.x) * -1;
                float zScale = hit.point.z - hitDrag.point.z;

                if (xScale < 0.0f && zScale < 0.0f)
                    _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 0));
                else if (xScale < 0.0f)
                    _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 180));
                else if (zScale < 0.0f)
                    _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(180, 0, 0));
                else
                    _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 0));

                _cubeSelection.transform.localScale = new Vector3(
                    Mathf.Abs(xScale),
                    1,
                    Mathf.Abs(zScale));
            }
        }

        if (Input.GetMouseButtonUp(0) && _cubeSelection)
        {
            RaycastHit[] hits = Physics.BoxCastAll(
                _cubeSelection.transform.position,
                _cubeSelection.transform.localScale,
                Vector3.up,
                Quaternion.identity,
                0f,
                layerMask);

            foreach (var el in hits)
            {
                units.Add(el.transform.gameObject);
                el.transform.GetChild(0).gameObject.SetActive(true);
            }

            Destroy(_cubeSelection);
        }
    }
}
