using System;
using System.Collections.Generic;
using System.Linq;

namespace Glitchborne.Extensions
{
    public static class RandomElementExtension
    {
        /// <summary>
        /// Получить случайный элемент из коллекции (оптимизированная версия).
        /// </summary>
        public static T GetRandomElement<T>(this IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            // Пробуем оптимизировать для List<T> (O(1) доступ к элементам)
            if (collection is IList<T> list)
            {
                if (list.Count == 0)
                    throw new InvalidOperationException("You are trying to get a random element from an empty collection.");

                return list[UnityEngine.Random.Range(0, list.Count)];
            }

            // Если коллекция — не список, используем Reservoir Sampling (O(n), без аллокаций)
            int count = 0;
            T selected = default;

            foreach (var element in collection)
            {
                count++;

                if (UnityEngine.Random.Range(0, count) == 0)
                {
                    selected = element;
                }
            }

            if (count == 0)
                throw new InvalidOperationException("You are trying to get a random element from an empty collection.");

            return selected;
        }


        /// <summary>
        /// Возвращает случайный элемент из коллекции, исключая элементы, равные excluded.
        /// Если ни одного элемента не найдено, выбрасывается InvalidOperationException.
        /// </summary>
        public static T GetRandomElementExcept<T>(this IEnumerable<T> collection, T excluded)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            bool found = false;
            T selected = default;
            int count = 0;

            // Проходим по коллекции один раз
            foreach (T element in collection)
            {
                // Пропускаем элемент, если он равен excluded
                if (comparer.Equals(element, excluded))
                    continue;

                count++; // считаем только элементы, не равные excluded

                // Каждый новый элемент выбирается с вероятностью 1/count
                if (UnityEngine.Random.Range(0, count) == 0)
                {
                    selected = element;
                    found = true;
                }
            }

            if (found == false)
                throw new InvalidOperationException("No element found in the collection that is not equal to the excluded value.");

            return selected;
        }

        /// <summary>
        /// Получить случайный элемент из коллекции, исключая указанные элементы.
        /// </summary>
        public static T GetRandomElementExcept<T>(this IEnumerable<T> collection, params T[] exclusions)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            // Оптимизация для List<T> (O(1) доступ к элементам)
            if (collection is IList<T> list)
            {
                List<T> filteredList = list.Except(exclusions).ToList();
                if (filteredList.Count == 0)
                    throw new InvalidOperationException("No available elements after exclusions.");

                return filteredList[UnityEngine.Random.Range(0, filteredList.Count)];
            }

            // Если коллекция — не список, используем Reservoir Sampling (O(n), без аллокаций)
            int count = 0;
            T selected = default;
            HashSet<T> exclusionSet = new HashSet<T>(exclusions); // O(1) поиск

            foreach (var element in collection)
            {
                if (exclusionSet.Contains(element)) continue; // Пропускаем исключённые

                count++;
                if (UnityEngine.Random.Range(0, count) == 0)
                {
                    selected = element;
                }
            }

            if (count == 0)
                throw new InvalidOperationException("No available elements after exclusions.");

            return selected;
        }
    }
}
