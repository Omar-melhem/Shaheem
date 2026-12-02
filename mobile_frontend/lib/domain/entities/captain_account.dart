// The captain's Admin-set rating and account-deletion outcomes as the SHAHM backend
// reports them (client revision D-A77, D-A78).

/// The captain's **current rating set by the Admin** (D-A77, owner decision
/// D-A86 of 2026-12-02): one value on the fixed 0..[scale] scale that the
/// Admin assigns from the Captains page — not an average of trips or
/// merchant reviews, and with no review count. The captain can read it but
/// never edit it; Admin notes are never part of this read.
///
/// Three distinct answers reach the app:
/// - rated: [value] is a finite number within 0..[scale] — a **0 is a real
///   rating**, never "missing";
/// - not rated yet: [value] is null (the Admin has not rated the captain);
/// - unknown: a failed, unconfigured or invalid read, which the use case
///   reports separately and which never reaches the UI as a value.
///
/// The object carries the server's values unchanged (never clamped, rounded
/// or rescaled); [isValid] says whether they may be shown.
class CaptainRating {
  const CaptainRating({this.value, this.ratedAt});

  /// The top of the rating scale (5 stars).
  static const double scale = 5;

  /// The Admin's current rating, or null when the captain is not rated yet.
  final double? value;

  /// When the Admin last set the rating, when the server sends it.
  final DateTime? ratedAt;

  /// Whether the answer is coherent: no value at all, or a finite value
  /// within 0..[scale].
  bool get isValid {
    final v = value;
    return v == null || (v.isFinite && v >= 0 && v <= scale);
  }

  /// Whether the Admin has rated the captain (only meaningful when
  /// [isValid]). A rating of 0 counts as rated.
  bool get isRated => value != null;
}

/// What the server reported after accepting a deletion request (D-A78).
enum AccountDeletionStatus {
  /// Accepted and still being processed: the account is **not** deleted
  /// yet. Session handling follows the server's contract (not invented).
  pending,

  /// The server confirmed the account and its associated personal data
  /// were deleted (or anonymized per the future contract).
  completed,
}
