using UnityEngine;

//проверяет, не выходит ли коллайдер объекта за границы карты при его предполагаемом размещении.
public class BoxBoundsValidator
{
    private const float HalfSizeMultiplier = 0.5f;
    private const int MinSampleCoordinate = -1;
    private const int MaxSampleCoordinate = 1;

    //проверяет находится ли объект внутри игрового поля(Шаблон уровня, BoxCollider проверяемого объекта, трансформ префаба,
    //Предполагаемая локальная позиция объекта относительно шаблона,
    //Предполагаемое локальное вращение объекта относительно шаблона)
    public bool Validate(LevelTemplate template, BoxCollider collider, Transform prefabTransform, Vector3 position, Quaternion rotation)
    {
        // Преобразуем предполагаемую локальную позицию объекта
        // относительно шаблона в мировые координаты.
        Vector3 worldPosition = template.transform.TransformPoint(position);

        // Преобразуем локальное вращение объекта относительно
        // шаблона в мировое вращение.
        Quaternion worldRotation = template.transform.rotation * rotation;

        // Вычисляем дополнительное вращение, необходимое
        // для перехода от исходного вращения префаба
        // к будущему мировому вращению объекта.
        Quaternion rotationOffset = worldRotation * Quaternion.Inverse(prefabTransform.rotation);

        // Вычисляем половину локального размера коллайдера
        // по каждой из трёх осей.
        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        for (int x = MinSampleCoordinate; x <= MaxSampleCoordinate; x++)//проходи сначла пока x <= 1 (получается на 1 итерации 1 = 1 идём дальше)
        {
            for (int y = MinSampleCoordinate; y <= MaxSampleCoordinate; y++)//пока y <= 1 (получается на 1 итерации 1 = 1 идём дальше)
            {
                for (int z = MinSampleCoordinate; z <= MaxSampleCoordinate; z++)//пока z <= 1 (получается на 1 итерации 1 = 1 идём дальше)
                {
                    Vector3 localPoint = collider.center + Vector3.Scale(halfSize, new Vector3(x, y, z));//центр коллайдера + Vector3.Scale, который покомпонентно переумножаем x, y, z), на 1 итерации будет 1
                    Vector3 prefabPoint = collider.transform.TransformPoint(localPoint);//из локальныхх координат мы перевеодим в мировые позицию коллайдера
                    Vector3 pointOffset = prefabPoint - prefabTransform.position;//позиция коллайдера в мировых координатах - позиция префаба
                    Vector3 worldPoint = worldPosition + rotationOffset * pointOffset;//мировая позиция шаблона + умноженный поврот шаблона  умножаем на метод который
                                                                                      //возвращает зщначение обратное переданному *
                                                                                      //вектор (позиция коллайдера в мировых координатах - позиция префаба)

                    if (template.MapBounds.Contains(worldPoint) == false)//если объект не внутри границ коллайдера
                        return false;//возвращаем фолз и выходим из цикла

                    //если объект внутри цикл прожолжаем
                }
            }
        }

        return true;
    }
}