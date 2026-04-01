class ComplianceRAGPipeline:
    def __init__(self):
        self.documents = [
            "Superannuation Guarantee (Administration) Act 1992 imposes a charge on employers who do not provide a minimum level of superannuation support for their employees.",
            "If an employee does not nominate a superfund, the employer must use a stapled superfund link from the ATO or their nominated default fund.",
            "Quarterly superannuation contributions must be paid by the 28th day following the end of the quarter to avoid the Superannuation Guarantee Charge (SGC).",
            "The super guarantee rate is 11.5% for the 2024-25 income year."
        ]

    def search(self, query: str) -> list[str]:
        # A simple naive keyword search mimicking a vector DB for MVP
        results = [doc for doc in self.documents if any(word.lower() in doc.lower() for word in query.split())]
        return results if results else ["No relevant legislative documents found in the compliance database."]

rag_pipeline = ComplianceRAGPipeline()
