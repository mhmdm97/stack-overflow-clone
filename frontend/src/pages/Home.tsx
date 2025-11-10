import { Link } from 'react-router-dom';

const Home = () => {
  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold">All Questions</h1>
        <Link to="/ask" className="btn-primary">
          Ask Question
        </Link>
      </div>

      <div className="card p-8 text-center">
        <p className="text-gray-600 dark:text-gray-400 mb-4">
          Home page with question list will be implemented here.
        </p>
        <p className="text-sm text-gray-500 dark:text-gray-500">
          Features: pagination, sorting, filtering, search
        </p>
      </div>
    </div>
  );
};

export default Home;
