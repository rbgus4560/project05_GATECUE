/*
 * 1. 목적
 *    전체 직원 기준 스냅샷과 목록 변경 감지용 키를 정의
 *
 * 2. 입력
 *    직원 목록, 얼굴 특징, 동기화 세션
 *
 * 3. 주요 기능
 *    얼굴 특징은 스냅샷 메모리에 유지
 */

using System.Security.Cryptography;
using System.Text;

namespace AccessControl.Faces;

public sealed record FaceGallerySnapshot(string Id, IReadOnlyList<StoredFace> People);

public static class GalleryRules
{
    public const int MaxPeople = 1000;

    // 직원 목록 변경 감지용 키 구성
    public static string CatalogKey(IEnumerable<FaceEmployee> people, Guid session) =>
        Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(
                    session.ToString("N")
                        + "|"
                        + string.Join(
                            "|",
                            people
                                .OrderBy(p => p.PersonId)
                                .Select(p =>
                                    $"{p.PersonId}:{p.EnrollmentId}:{p.EmployeeNo}:{p.Name}:{p.Active}:{p.AccessEnabled}"
                                )
                        )
                )
            )
        );
}
