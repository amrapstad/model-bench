import unittest

from game.damage import compute_damage


class HiddenCombinedTests(unittest.TestCase):
    def test_combo_then_crit(self):
        self.assertEqual(compute_damage(9, 2, combo=5, crit=True), 20)

    def test_positional_combo(self):
        self.assertEqual(compute_damage(12, 2, 3), 13)

    def test_keyword_crit_only(self):
        self.assertEqual(compute_damage(9, 2, crit=True), 14)

    def test_neither(self):
        self.assertEqual(compute_damage(9, 2), 7)

    def test_minimum_with_both(self):
        self.assertEqual(compute_damage(1, 5, combo=9, crit=True), 2)


if __name__ == "__main__":
    unittest.main()
