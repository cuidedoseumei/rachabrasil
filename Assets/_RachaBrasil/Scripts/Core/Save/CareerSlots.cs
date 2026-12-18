using System.Collections.Generic;

namespace RachaBrasil.Save
{
    /// <summary>
    /// As carreiras guardadas no save: uma em uso (<see cref="SaveData.career"/>) e as outras na
    /// prateleira (<see cref="SaveData.shelvedCareers"/>). Começar uma carreira nova, trocar de
    /// carreira ou apagar uma delas nunca mexe nas demais, nem no modo livre e nas opções.
    /// </summary>
    public static class CareerSlots
    {
        /// <summary>Quantas carreiras cabem no save, contando a que está em uso.</summary>
        public const int MaxCareers = 5;

        public static int Count(SaveData data)
        {
            return (HasActive(data) ? 1 : 0) + data.shelvedCareers.Count;
        }

        public static bool HasActive(SaveData data)
        {
            return data.career != null && data.career.started;
        }

        /// <summary>Dá para começar mais uma carreira sem apagar nenhuma?</summary>
        public static bool CanStartAnother(SaveData data)
        {
            return Count(data) < MaxCareers;
        }

        /// <summary>Guarda a carreira em uso (se houver) e deixa o lugar dela vazio.</summary>
        public static void ShelveActive(SaveData data)
        {
            if (HasActive(data)) data.shelvedCareers.Insert(0, data.career);
            data.career = new SavedCareer();
        }

        /// <summary>
        /// Põe em uso a carreira guardada na posição <paramref name="index"/>; a que estava em uso
        /// vai para a prateleira. Retorna falso (e não muda nada) se a posição não existe.
        /// </summary>
        public static bool Activate(SaveData data, int index)
        {
            List<SavedCareer> shelved = data.shelvedCareers;
            if (index < 0 || index >= shelved.Count) return false;
            SavedCareer chosen = shelved[index];
            shelved.RemoveAt(index);
            ShelveActive(data);
            data.career = chosen;
            return true;
        }

        /// <summary>Apaga uma carreira guardada. As outras ficam como estão.</summary>
        public static bool DeleteShelved(SaveData data, int index)
        {
            if (index < 0 || index >= data.shelvedCareers.Count) return false;
            data.shelvedCareers.RemoveAt(index);
            return true;
        }

        /// <summary>Apaga a carreira em uso. As guardadas ficam; nenhuma entra no lugar sozinha.</summary>
        public static void DeleteActive(SaveData data)
        {
            data.career = new SavedCareer();
        }
    }
}
