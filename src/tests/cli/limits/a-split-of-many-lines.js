// Forty thousand characters into twenty thousand pieces. A split is charged for the text it reads, once. It was
// charged for the rest of the text at every piece, four hundred million here, and the run ended.
'a,'.repeat(20000).split(',').length;
