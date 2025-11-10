const AskQuestion = () => {
  return (
    <div>
      <h1 className="text-3xl font-bold mb-6">Ask a Question</h1>
      <div className="card p-8 text-center">
        <p className="text-gray-600 dark:text-gray-400 mb-4">
          Question creation form with markdown editor will be implemented here.
        </p>
        <p className="text-sm text-gray-500 dark:text-gray-500">
          Features: title, body (markdown), tags (autocomplete), validation
        </p>
      </div>
    </div>
  );
};

export default AskQuestion;
