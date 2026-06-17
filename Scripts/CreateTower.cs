using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateTower : MonoBehaviour
{
    [SerializeField] LayerMask layer;
    [SerializeField] Material green;
    [SerializeField] Material normal;
    [SerializeField] Material red;

    MeshRenderer mesh;
    private int overlappingTowers = 0;

    private void Start()
    {
        transform.GetChild(0).gameObject.SetActive(false);
        mesh = GetComponent<MeshRenderer>();
        mesh.material = green;

        CheckInitialOverlap();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.R)) transform.Rotate(Vector3.up * 100f * Time.deltaTime);


        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, layer))
        {
            transform.position = hit.point;

            if (Input.GetKeyDown(KeyCode.E) && overlappingTowers == 0)
            {
                mesh.material = normal;
                GetComponent<Tower>().enabled = true;
                transform.GetChild(0).gameObject.SetActive(true);
                CreateMap map = GameObject.FindGameObjectWithTag("Map").GetComponent<CreateMap>();
                map.CreateNavMeshSurface();
                Destroy(this);
            }
        }
    }

    private void CheckInitialOverlap()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 0.5f);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject != this.gameObject && hitCollider.CompareTag("Tower"))
            {
                overlappingTowers++;
            }
        }

        UpdateMaterial();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tower"))
        {
            overlappingTowers++;
            UpdateMaterial();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Tower"))
        {
            overlappingTowers--;
            UpdateMaterial();
        }
    }

    private void UpdateMaterial()
    {
        if (overlappingTowers > 0)
        {
            mesh.material = red;
        }
        else
        {
            mesh.material = green;
        }
    }
}
